/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Perspective-staggered architectural light columns glide past one another in spring-coupled vertical cascades, parting cleanly around a pitch-black central frame for stage branding. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.08, "MAX": 0.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.2, "MAX": 0.7 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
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
    
    float dir = sign(uDirection + 0.001);
    float xAbs = abs(uv.x);
    
    // Tube grid indexing
    float colWidth = 1.0 / max(uTubeCount, 4.0);
    float colIdx = floor(xAbs / colWidth);
    float cellX = fract(xAbs / colWidth) - 0.5;
    
    vec3 col = vec3(0.0);
    
    // Vertical piston wave motion
    float phase = colIdx * 0.45 + t * 2.0 * dir;
    float yGlide = sin(phase) * 0.25;
    float segY = fract((uv.y - yGlide) / uSegLen) - 0.5;
    
    // Capsule tube distance
    float tubeDX = abs(cellX * colWidth) - 0.006;
    float tubeDY = abs(segY * uSegLen) - (uSegLen * 0.35 + bass * 0.05);
    float d = max(tubeDX, tubeDY);
    
    float edge = max(fwidth(d), 1e-4);
    float core = smoothstep(edge, -edge, d);
    float halo = (uGlow * 0.003) / (max(tubeDX, 0.0) + 0.004) * smoothstep(uSegLen * 0.48, 0.0, abs(segY * uSegLen));
    
    vec3 iceCyan = vec3(0.1, 0.85, 1.0);
    vec3 sapphire = vec3(0.05, 0.3, 0.95);
    vec3 tubeCol = mix(iceCyan, sapphire, fract(colIdx * 0.3));
    
    col = (tubeCol * core + tubeCol * halo) * (1.0 + bass * 0.8);
    col += vec3(1.0) * core * 0.7;
    
    // Clean horizontal center gap cutout for logo
    float gapMask = smoothstep(uCenterGap * 0.5, uCenterGap * 0.5 + 0.06, abs(uv.x));
    col *= gapMask;
    
    // Lateral boundary fade
    col *= smoothstep(0.9, 0.65, abs(uv.x));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
