/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic Pendulum Orbs", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    int count = int(uOrbCount + 0.5);

    for (int i = 0; i < 20; i++) {
        if (i >= count) continue;
        float fi = float(i);
        float freq = 1.0 + fi * uDetune;
        float angle = sin(t * freq) * (0.8 + fi * 0.02);
        
        vec2 pivot = vec2(-0.8 + fi * 0.12, 0.8);
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * 1.2;
        
        vec2 pa = uv - pivot;
        vec2 ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float dThread = length(pa - ba * h);
        float threadGlow = 0.001 / (dThread * dThread + 1e-4);
        
        float dOrb = length(uv - orbPos);
        float orbGlow = uOrbSize / (dOrb * dOrb + 1e-4);
        
        vec3 orbColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / 20.0);
        col += orbColor * (orbGlow * 0.05 + threadGlow * 0.01) * (1.0 + audioBoost * 2.0);
        
        if (dOrb < uOrbSize * 2.0) {
            col += vec3(1.0) * (1.0 - dOrb / (uOrbSize * 2.0)) * (1.0 + audioBoost);
        }
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
