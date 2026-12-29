/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic pendulum orbs with suspension threads on pitch black.", "CATEGORIES": ["PENDULUM"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 1.0 + fi * uDetune;
        float angle = sin(t * freq) * (0.6 + 0.02 * fi);
        
        vec2 pivot = vec2(-0.4 + fi * (0.8 / max(uOrbCount - 1.0, 1.0)), 0.5);
        vec2 pos = pivot + vec2(sin(angle), -cos(angle)) * 0.6;
        
        // Thread segment
        vec2 pa = uv - pivot;
        vec2 ba = pos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float dThread = length(pa - ba * h);
        float threadAlpha = smoothstep(0.003, 0.001, dThread);
        col += vec3(0.2, 0.4, 0.7) * threadAlpha * 0.4;
        
        // Orb core
        float dOrb = length(uv - pos);
        float audioBoost = shapeAudio(uAudioMid);
        float size = uOrbSize * (1.0 + audioBoost * 0.5);
        float orbGlow = smoothstep(size, 0.0, dOrb) + 0.005 / (dOrb * dOrb + 0.001);
        
        vec3 orbCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fract(fi * 0.37));
        orbCol += vec3(1.0) * step(dOrb, size * 0.5);
        col += orbCol * orbGlow * (0.8 + audioBoost);
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
