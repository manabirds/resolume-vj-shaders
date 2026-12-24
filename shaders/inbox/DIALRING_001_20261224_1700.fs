/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric glowing HUD chronograph", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    if (r > uCenterGap) {
        float t = TIME * uSpeed * uDirection;
        float ringId = floor(r * uRingCount);
        float ringDist = fract(r * uRingCount) - 0.5;
        float ring = smoothstep(0.05, 0.0, abs(ringDist));
        float ticks = step(0.7, abs(sin(theta * uTickDensity + t)));
        float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
        col = vec3(0.1, 0.7, 1.0) * ring * (ticks + 0.5) * uGlow * (1.0 + audioMod);
    }
    col = col / (1.0 + col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
