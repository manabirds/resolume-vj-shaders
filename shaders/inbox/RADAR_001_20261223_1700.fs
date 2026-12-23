/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep with concentric range rings and target blips.",
  "CATEGORIES": ["Radar", "Overlay"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;
    
    float rings = abs(sin(r * uRings * TWO_PI)) * smoothstep(0.5, 0.0, r);
    
    float sweepAngle = mod(-t, TWO_PI);
    float diff = mod(sweepAngle - theta, TWO_PI);
    float sweep = exp(-uSweepFade * diff) * smoothstep(0.5, 0.0, r);
    
    float audioVal = shapeAudio(uAudioHigh);
    vec3 col = vec3(0.0, 0.9, 0.6) * rings;
    col += vec3(0.2, 1.0, 0.8) * sweep * (1.0 + audioVal * 1.5);
    
    for (int i = 0; i < 8; i++) {
        if (float(i) >= uBlipCount) continue;
        float fi = float(i);
        vec2 blipPos = vec2(sin(fi * 1.5), cos(fi * 2.2)) * (0.15 + fi * 0.04);
        float dBlip = length(uv - blipPos);
        float blip = smoothstep(0.015, 0.0, dBlip);
        col += vec3(1.0, 1.0, 1.0) * blip * (1.0 + audioVal * 2.0);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
