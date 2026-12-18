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
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 loopMotion = vec2(cos(t), sin(t)) * uOffset;
    
    float d1 = length(uv - loopMotion);
    float d2 = length(uv + loopMotion);
    float wave1 = sin(d1 * uDensity - t * 4.0);
    float wave2 = sin(d2 * uDensity + t * 4.0);
    
    float ang = t * 0.5;
    vec2 rotUV = mat2(cos(ang), -sin(ang), sin(ang), cos(ang)) * uv;
    float gridLines = sin(rotUV.x * uDensity * 1.4);
    
    float pattern = (wave1 + wave2) * 0.5 * gridLines;
    float beam = exp(-abs(pattern) * uSharpness);
    
    float audio = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5);
    beam *= (1.0 + audio * 2.0);
    
    vec3 cCyan = vec3(0.0, 0.95, 1.0);
    vec3 cMagenta = vec3(1.0, 0.1, 0.6);
    vec3 col = mix(cCyan, cMagenta, clamp(pattern * 0.5 + 0.5, 0.0, 1.0)) * beam;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
