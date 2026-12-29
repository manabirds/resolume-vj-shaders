/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 3 Overlay / Blend: Add or Screen - Apollonian gasket fractal with glowing rings.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float s = 1.0;
    for (int i = 0; i < 6; i++) {
        p = abs(p - floor(p + 0.5) + uFoldOffset);
        float k = max(dot(p, p), 0.0001);
        p /= k;
        s *= k;
    }
    
    float d = length(p) / s;
    float glow = uGlow / (abs(d) + 0.001);
    glow *= (1.0 + audioBoost * 2.0);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * glow + vec3(1.0, 0.6, 0.1) * smoothstep(0.1, 0.0, d);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
