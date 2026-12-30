/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A hovering spherical-lens optical dome refracts curved high-contrast arc gratings through rolling torsional phase slips, sculpting hypnotic depth over sparse surrounding blackness. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    float bass = shapeAudio(uAudioLow);
    
    // Fisheye spherical lens kernel
    float r = length(uv);
    float domeR = 0.55 + bass * 0.05;
    float mask = smoothstep(domeR, domeR - 0.08, r);
    
    vec2 warpedUV = uv;
    if (r < domeR) {
        float normR = r / domeR;
        float theta = atan(uv.y, uv.x) + sin(t * 2.0) * 0.2 * (1.0 - normR);
        float distortedR = pow(normR, max(uBulge, 0.1)) * domeR;
        warpedUV = vec2(cos(theta), sin(theta)) * distortedR;
    }
    
    // Opposing chevron shear phase
    float phaseSlip = sin(t * 1.5 + warpedUV.y * 3.0) * 0.35;
    float grating = sin((warpedUV.x + phaseSlip) * uArcFreq + t * 4.0) * sin(warpedUV.y * (uArcFreq * 0.7));
    
    float edge = max(fwidth(grating), 0.002);
    float zebra = smoothstep(0.0, edge * 2.0, grating);
    
    vec3 white = vec3(0.95, 0.98, 1.0);
    vec3 cyan = vec3(0.0, 0.85, 1.0);
    vec3 uvFringe = vec3(0.6, 0.1, 0.95);
    
    vec3 col = mix(vec3(0.0), white, zebra);
    col += cyan * (1.0 - zebra) * smoothstep(0.1, 0.0, abs(grating)) * (1.2 + bass);
    col += uvFringe * smoothstep(0.05, 0.0, abs(grating - 0.2)) * uGlow;
    
    col *= mask;
    
    // Safe center dim mask
    col *= mix(1.0, smoothstep(0.05, 0.28, r), uCenterDim);
    
    // Tone, black clip, alpha
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
