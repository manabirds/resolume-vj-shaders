/*{ "ISFVSN": "2.0", "DESCRIPTION": "High-saturation fluid ribbons swirl inward through recursive domain-warped turbulence.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 p = uv;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        p += vec2(sin(p.y * fi + t), cos(p.x * fi - t)) / fi * 0.4;
    }
    float pat = sin(p.x * 6.0 + p.y * 6.0 + t);
    vec3 col = mix(vec3(0.1, 0.0, 0.3), vec3(0.0, 0.9, 1.0), pat * 0.5 + 0.5);
    col += vec3(0.8, 0.2, 0.9) * abs(sin(p.x - p.y + t)) * (0.5 + kick);
    col = acesApprox(col * uGlow);
    gl_FragColor = vec4(col, 1.0);
}
