/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "45-Degree Isometric Wave Mesh [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.8, 0.95, 1.0, 1.0] }
  ]
}*/
const float PI = 3.14159265359;

mat2 rot45 = mat2(0.707106, -0.707106, 0.707106, 0.707106);

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // 45-degree isometric coordinate
    vec2 iso = rot45 * uv * uScale;
    vec3 accum = vec3(0.0);
    
    // 12 sine-wave interference ribbons
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float phaseOff = fi * (PI / 6.0);
        float amp = (uAmplitude + audio * 0.15) * sin(iso.x * 0.4 + t + phaseOff);
        
        float lineDist = abs(iso.y - (fi - 6.0) * 1.1 - amp * 2.5);
        float lineGlow = 0.04 / (lineDist * lineDist * 40.0 + 0.03);
        
        accum += mix(primaryColor.rgb, accentColor.rgb, fi / 12.0) * lineGlow;
    }
    
    // Micro crosshair SDF at grid intersections
    vec2 gridFrac = fract(iso) - 0.5;
    float crossH = min(max(abs(gridFrac.x) - uNodeSize * 2.0, abs(gridFrac.y) - uNodeSize * 0.3),
                       max(abs(gridFrac.y) - uNodeSize * 2.0, abs(gridFrac.x) - uNodeSize * 0.3));
    float node = smoothstep(0.005, 0.0, crossH);
    accum += accentColor.rgb * node * 1.8;
    
    // Black floor clipping
    float luma = dot(accum, vec3(0.299, 0.587, 0.114));
    accum *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(accum.r, max(accum.g, accum.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(accum, alpha);
}
