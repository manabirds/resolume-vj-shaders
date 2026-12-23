/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythm pendulum orbs and suspension threads.",
  "CATEGORIES": ["Pendulum", "Overlay"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    float audioBoost = shapeAudio(uAudioMid);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 1.5 + fi * uDetune;
        float angle = 0.5 * sin(tCircle.x * freq + fi * 0.3) * (1.0 + audioBoost * 0.2);
        
        vec2 pivot = vec2(-0.4 + fi * 0.06, 0.5);
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * 0.6;
        
        // Thread SDF
        vec2 pa = uv - pivot;
        vec2 ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float dThread = length(pa - ba * h);
        float threadMask = smoothstep(0.003, 0.001, dThread);
        
        // Orb SDF
        float dOrb = length(uv - orbPos);
        float orbMask = smoothstep(uOrbSize, uOrbSize * 0.3, dOrb);
        
        vec3 orbCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fi / 20.0);
        col += orbCol * orbMask * (1.0 + audioBoost * 2.0);
        col += vec3(0.5, 0.9, 1.0) * threadMask * 0.5;
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
