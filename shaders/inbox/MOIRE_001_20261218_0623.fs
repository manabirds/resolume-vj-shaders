/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Contrast Moire Laser Interference",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float fft = pow(clamp(max(uAudioFFT, audioHigh), 0.0, 1.0), 2.5);

    vec2 cPos = vec2(cos(t), sin(t)) * uOffset * 0.5;
    float r1 = length(uv - cPos);
    float r2 = length(uv + cPos);

    float wave1 = sin(r1 * uDensity - t * 2.0);
    float rotA = t * 0.5;
    vec2 rotUV = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA)) * uv;
    float wave2 = sin(rotUV.x * uDensity * 1.2 + wave1 * (1.0 + fft * 2.0));

    float moire = wave1 * wave2;
    float beams = exp(-abs(moire) * uSharpness);
    beams = beams / (beams + fwidth(beams) * 4.0 + 0.001);

    vec3 color = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.283 + r1 * 4.0 + hueShift * 6.283);
    vec3 col = color * beams * (1.2 + fft * 2.0);
    col *= smoothstep(1.2, 0.7, length(uv));

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
