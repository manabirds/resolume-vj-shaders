/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic pendulum orbs suspended from top pivots.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const int MAX_ORBS = 20;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec3 col = vec3(0.0);
    for (int i = 0; i < MAX_ORBS; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 1.0 + fi * uDetune;
        float xPos = (fi - uOrbCount * 0.5) * 0.07;
        float angle = sin(t * freq) * 0.8;
        vec2 pivot = vec2(xPos, 0.5);
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * 0.6;
        float dOrb = length(uv - orbPos);
        float orb = smoothstep(uOrbSize, uOrbSize * 0.5, dOrb);
        vec2 pa = uv - pivot, ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float thread = smoothstep(0.003, 0.0, length(pa - ba * h));
        col += vec3(0.0, 0.8, 1.0) * orb * (1.0 + shapeAudio(uAudioMid) * 3.0);
        col += vec3(0.7, 0.2, 1.0) * thread * 0.5;
    }
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
