/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "45-degree isometric acoustic interference wave mesh [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

mat2 rot45 = mat2(0.70710678, -0.70710678, 0.70710678, 0.70710678);

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 rUV = rot45 * uv * uScale;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float cycle = loopProgress * 6.2831853;
    float amp = uAmplitude * (1.0 + shapeAudio(uAudioMid) * 1.5);
    
    vec3 col = vec3(0.0);
    
    // Interference ribbons in constant loop
    for (int i = 0; i < 12; i++) {
        float fi = float(i) - 6.0;
        float lineY = fi * 0.7;
        float waveY = lineY + sin(rUV.x * 0.8 + cycle + fi * 0.5) * amp;
        float dist = abs(rUV.y - waveY);
        
        float glow = 0.003 / (dist + 0.008);
        col += vec3(0.1, 0.65, 1.0) * glow * 0.5;
    }
    
    // Node crosshairs
    vec2 gridID = floor(rUV);
    vec2 gridFrac = fract(rUV) - 0.5;
    float crossHair = min(abs(gridFrac.x), abs(gridFrac.y));
    float crossGlow = smoothstep(uNodeSize, 0.0, crossHair) * smoothstep(0.35, 0.0, length(gridFrac));
    
    col += vec3(0.9, 0.98, 1.0) * crossGlow * 1.4;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
