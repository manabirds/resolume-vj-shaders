/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Analytic magnetic dipole flux stream lines [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.15, "MAX": 0.8 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 40.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float cycle = loopProgress * 6.2831853;
    
    vec2 pA = uv - vec2(0.0, uPoleDist);
    vec2 pB = uv + vec2(0.0, uPoleDist);
    
    float angleA = atan(pA.y, pA.x);
    float angleB = atan(pB.y, pB.x);
    float psi = cos(angleA) - cos(angleB);
    
    float fluxVal = psi * uFieldDensity;
    float fluxFract = fract(fluxVal) - 0.5;
    float lineDist = abs(fluxFract) / max(fwidth(fluxVal), 1e-4);
    float line = smoothstep(1.2, 0.0, lineDist);
    
    float pulse = sin(psi * 35.0 - cycle * uPulseRate) * 0.5 + 0.5;
    pulse = pow(pulse, 4.0) * (1.0 + shapeAudio(uAudioLow) * 2.2);
    
    float poleCore = 0.003 / (length(pA) + 0.03) + 0.003 / (length(pB) + 0.03);
    
    vec3 colCyan = vec3(0.1, 0.85, 1.0);
    vec3 colCobalt = vec3(0.08, 0.25, 0.85);
    vec3 colWhite = vec3(0.95, 0.98, 1.0);
    vec3 colViolet = vec3(0.7, 0.15, 0.9);
    
    vec3 col = colCyan * line * 0.9;
    col += mix(colCobalt, colViolet, sin(psi * 4.0) * 0.5 + 0.5) * exp(-abs(fluxFract) * (10.0 / uGlow));
    col += colWhite * pulse * line * 1.5;
    col += colCyan * poleCore * 2.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
