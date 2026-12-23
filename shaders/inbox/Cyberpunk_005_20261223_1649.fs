/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Cyberpunk EDM Neon Hex Tunnel", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopP = mod(TIME * speed * 0.5, 8.0) / 8.0;
    float t = loopP * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float audioBoost = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uPulse;
    float z = fract(1.0 / (r + 0.01) - TIME * speed * 0.4);
    float d = abs(fract(z * 6.0) - 0.5);
    float line = smoothstep(0.05, 0.0, d) * smoothstep(0.8, 0.1, r);
    float star = pow(abs(cos(a * 3.0 + t)), 4.0) * smoothstep(0.6, 0.0, r);
    vec3 colBase = primaryColor.rgb;
    vec3 col = (colBase * line + vec3(1.0, 0.1, 0.8) * star) * (1.0 + audioBoost * 2.0) * uGlow;
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
