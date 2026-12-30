/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Twin hyperbolic crescent lobes packed with recursively inverted tangent outlines flank an asymmetric pitch-black central vault as discrete inversion pulses ripple outward through fine luminous shells. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    float kick = shapeAudio(uAudioLow);
    
    // Hyperbolic split & Poincare-like inversion
    vec2 p = uv * uScale;
    p.x = abs(p.x) - 0.38 - kick * 0.08;
    
    // Stepped discrete snap rotation
    float snapAngle = floor(t * 1.5) * 0.261799 + 0.1 * sin(t * 3.0);
    float c = cos(snapAngle), s_ang = sin(snapAngle);
    p = mat2(c, -s_ang, s_ang, c) * p;
    
    float scale = 1.0;
    float minD = 1000.0;
    
    for (int i = 0; i < 7; i++) {
        p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.25;
        float r2 = dot(p, p);
        float k = (1.18 + kick * 0.25) / max(r2, 0.0001);
        p *= k;
        scale *= k;
        float ringDist = abs(length(p) - 0.7) / scale;
        minD = min(minD, ringDist);
    }
    
    float sharpEdge = abs(minD) / max(fwidth(minD), 1e-4);
    float core = exp(-sharpEdge * 0.45) * 1.8;
    float bloom = uGlow / (minD + 0.001);
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.85, 1.0);
    vec3 gold = vec3(1.0, 0.75, 0.25);
    vec3 white = vec3(1.0, 1.0, 1.0);
    
    col += cyan * (bloom * 0.6 + core * 0.4);
    col += gold * (bloom * 0.3);
    col += white * (core * 0.7);
    
    // Central vault aperture mask
    float centerHole = smoothstep(0.25, 0.45, length(uv));
    col *= centerHole;
    
    // Black floor cut
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
