/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped refractive glass ridges sweep outward with razor-sharp prismatic color dispersion bands framing an immaculate pitch-black central viewing window.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float ang = atan(uv.y, uv.x);
    float t = mod(TIME * speed * 0.5, 8.0);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float bass = shapeAudio(audioBass);
    float med = shapeAudio(audioMed);
    float high = shapeAudio(audioHigh);
    float ringPh = r * uRingDensity - t * 2.0 - bass * 1.5;
    float saw = fract(ringPh);
    float edge = fwidth(ringPh);
    float ringMask = smoothstep(0.0, edge * 2.0, saw) * smoothstep(1.0, 1.0 - edge * 2.0, saw);
    float sweep = sin(ang * 3.0 - t * uSweepSpeed * 2.0 + med * 3.14) * 0.5 + 0.5;
    vec3 col = vec3(0.0);
    col.r += ringMask * sweep * (1.0 + uDispersion * high);
    col.g += ringMask * sweep;
    col.b += ringMask * sweep * (1.0 - uDispersion * high);
    col *= uGlow * (1.0 + bass * 0.8);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(smoothstep(0.02, 0.08, lum) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * alpha, alpha);
}
