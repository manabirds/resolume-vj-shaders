/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 loopTime = vec2(cos(t), sin(t)) * uOffset;

    vec2 p1 = uv - loopTime;
    vec2 p2 = uv + loopTime;
    float d1 = length(p1);
    float d2 = length(p2);

    float audio = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    float freq = uDensity * (1.0 + audio * 0.4);

    float wave1 = sin(d1 * freq - t * 3.0);
    float wave2 = sin(d2 * freq + t * 3.0);
    float moire = wave1 * wave2;

    float beam = exp(-abs(moire) * uSharpness);
    float ringMask = exp(-length(uv) * 1.8);

    vec3 colCyan = vec3(0.0, 0.9, 1.0);
    vec3 colViolet = vec3(0.85, 0.15, 1.0);
    vec3 col = mix(colCyan, colViolet, 0.5 + 0.5 * sin(d1 * 6.0 - t * 2.0));
    col *= beam * ringMask * (1.2 + audio * 2.0);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
