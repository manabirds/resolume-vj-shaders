/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic LED Halo Rings Stack", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": -5.0, "MAX": 5.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 spectralDispersion(float x, float disp) { return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5; }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audioKick = shapeAudio(audioBass);
    vec3 col = vec3(0.0);
    const int NUM_RINGS = 7;
    for(int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i) - 3.0;
        float yOffset = fi * 0.18 + sin(t * 0.5 + fi) * 0.05 * uTiltAmp;
        float radius = 0.55 + 0.05 * cos(fi + t);
        float aspectY = 0.35 + 0.1 * sin(t + fi * 0.5);
        vec2 p = uv - vec2(0.0, yOffset);
        p.y /= max(aspectY, 0.1);
        float dist = abs(length(p) - radius);
        float f = fwidth(dist);
        float ringShape = 1.0 - smoothstep(0.0, max(uGlow, f), dist);
        float angle = atan(p.y, p.x);
        float segCoord = angle * 0.318309886 + 0.5 + t * uChaseSpeed * 0.2;
        float cellId = floor(segCoord * uSegCount);
        float cellHash = fract(sin(cellId * 127.1) * 43758.5453);
        float segPulse = step(0.3, fract(segCoord * uSegCount));
        vec3 ringColor = spectralDispersion(cellHash * 6.28 + t, 0.4);
        float depthAtten = 1.0 - abs(fi) * 0.12;
        col += ringShape * segPulse * ringColor * (1.0 + audioKick * 1.5) * depthAtten;
    }
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
