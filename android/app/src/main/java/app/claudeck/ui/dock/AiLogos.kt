package app.claudeck.ui.dock

import android.content.Context
import android.graphics.Canvas
import android.graphics.Color
import android.graphics.LinearGradient
import android.graphics.Paint
import android.graphics.RectF
import android.graphics.Shader
import android.view.View
import androidx.core.graphics.PathParser
import app.claudeck.domain.model.AiService

/**
 * Logos simplificados de cada IA, dibujados con trazos (sin imágenes): disco del color de la marca con el símbolo
 * en blanco. Son aproximaciones, no los logos oficiales: para usar los oficiales alcanza con reemplazar `draw`.
 */
object AiLogos {
    private val fill = Paint(Paint.ANTI_ALIAS_FLAG)
    private val stroke = Paint(Paint.ANTI_ALIAS_FLAG).apply {
        style = Paint.Style.STROKE
        strokeCap = Paint.Cap.ROUND
        strokeJoin = Paint.Join.ROUND
    }

    fun background(svc: AiService): Int = when (svc) {
        AiService.CLAUDE -> 0xFFD97757.toInt()
        AiService.CHATGPT -> 0xFF10A37F.toInt()
        AiService.GEMINI -> 0xFFFFFFFF.toInt()
        AiService.GROK -> 0xFF000000.toInt()
        AiService.DEEPSEEK -> 0xFF4D6BFE.toInt()
        AiService.REPLIT -> 0xFFF26207.toInt()
    }

    private fun path(data: String) = PathParser.createPathFromPathData(data)

    private val claude = path("M20,8 L20,13 M20,27 L20,32 M8,20 L13,20 M27,20 L32,20 M11.5,11.5 L15,15 M25,25 L28.5,28.5 M28.5,11.5 L25,15 M15,25 L11.5,28.5")
    private val gptOuter = path("M20,7 L31.3,13.5 L31.3,26.5 L20,33 L8.7,26.5 L8.7,13.5 Z")
    private val gptInner = path("M20,14 L25.5,17 L25.5,23 L20,26 L14.5,23 L14.5,17 Z")
    private val star = path("M20,6 C20,14 24,20 34,20 C24,20 20,26 20,34 C20,26 16,20 6,20 C16,20 20,14 20,6 Z")
    private val slash = path("M9,33 L31,7")
    private val whale = path("M7,22 C7,14 14,10 22,12 C27,13 30,16 33,15 C32,19 33,22 31,25 C28,30 20,31 14,29 C10,28 7,26 7,22 Z")

    /** Dibuja el logo de [svc] como un disco de radio [r] centrado en ([cx], [cy]). */
    fun draw(c: Canvas, svc: AiService, cx: Float, cy: Float, r: Float) {
        fill.shader = null
        fill.style = Paint.Style.FILL
        fill.color = background(svc)
        c.drawCircle(cx, cy, r, fill)
        c.save()
        c.translate(cx - r, cy - r)
        c.scale(r / 20f, r / 20f) // de acá en más, un cuadro de 40 × 40
        stroke.color = Color.WHITE
        fill.color = Color.WHITE
        when (svc) {
            AiService.CLAUDE -> {
                stroke.strokeWidth = 3f
                c.drawPath(claude, stroke)
            }
            AiService.CHATGPT -> {
                stroke.strokeWidth = 2.5f
                c.drawPath(gptOuter, stroke)
                stroke.strokeWidth = 2f
                c.drawPath(gptInner, stroke)
            }
            AiService.GEMINI -> {
                fill.shader = LinearGradient(8f, 8f, 32f, 32f, intArrayOf(0xFF4285F4.toInt(), 0xFF9B72CB.toInt(), 0xFFD96570.toInt()), null, Shader.TileMode.CLAMP)
                c.drawPath(star, fill)
                fill.shader = null
            }
            AiService.GROK -> {
                stroke.strokeWidth = 3f
                c.drawCircle(20f, 20f, 10.5f, stroke)
                c.drawPath(slash, stroke)
            }
            AiService.DEEPSEEK -> {
                c.drawPath(whale, fill)
                fill.color = background(AiService.DEEPSEEK)
                c.drawCircle(25f, 17f, 1.6f, fill)
            }
            AiService.REPLIT -> {
                c.drawRoundRect(RectF(9f, 8f, 22f, 16f), 2.5f, 2.5f, fill)
                c.drawRoundRect(RectF(9f, 16.5f, 31f, 24.5f), 2.5f, 2.5f, fill)
                c.drawRoundRect(RectF(9f, 25f, 22f, 33f), 2.5f, 2.5f, fill)
            }
        }
        c.restore()
    }
}

/**
 * Círculo con el logo de una IA, del mismo tamaño que los de las cuentas. Con [ring] lleva un anillo del color de
 * la cuenta activa (la IA elegida / el botón de cambio de IA).
 */
class AiLogoView(context: Context) : View(context) {
    var service: AiService = AiService.CLAUDE
        set(value) { field = value; invalidate() }
    var ringColor: Int = Color.TRANSPARENT
        set(value) { field = value; invalidate() }
    var ring: Boolean = true
        set(value) { field = value; invalidate() }

    private val ringPaint = Paint(Paint.ANTI_ALIAS_FLAG).apply { style = Paint.Style.STROKE }

    override fun onDraw(canvas: Canvas) {
        val d = resources.displayMetrics.density
        val cx = width / 2f
        val cy = height / 2f
        val ringW = 2f * d
        val disk = minOf(width, height) / 2f - (if (ring) ringW * 2f else 0f)
        AiLogos.draw(canvas, service, cx, cy, disk)
        if (ring) {
            ringPaint.color = ringColor
            ringPaint.strokeWidth = ringW
            canvas.drawCircle(cx, cy, disk + ringW * 1.5f, ringPaint)
        }
    }
}
