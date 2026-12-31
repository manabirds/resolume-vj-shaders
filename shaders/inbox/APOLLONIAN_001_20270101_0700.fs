/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Iterative tangent-circle rings nest infinitely inward to form a glowing Apollonian gasket fractal framing an expansive, empty dark core.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float s = 1.0;
    
    for (int i = 0; i < 7; i++) {
        p = -1.0 + 2.0 * fract(p * 0.5 + 0.5);
        float r2 = dot(p, p);
        float k = max(1.1 / (r2 + 0.05 + audioBoost * 0.1), 0.5);
        p *= k;
        s *= k;
    }
    
    float d = abs(length(p) - 1.0) / s;
    float glow = uGlow / max(d, 0.001);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * glow;
    col += vec3(0.9, 0.7, 0.2) * glow * 0.5;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
