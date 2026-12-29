/*{ "ISFVSN": "2.0", "DESCRIPTION": "An infinite non-Euclidean {3,8} polygon tiling compresses harmoniously within a glowing golden rim. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    if (r > 0.95) {
        gl_FragColor = vec4(vec3(1.0, 0.85, 0.3) * uGlow, 1.0);
        return;
    }
    vec2 p = uv * uScale;
    for(int i=0; i<6; i++) {
        float d2 = dot(p, p);
        if (d2 < 1.0) p = p * 2.0 / (1.0 + d2) - vec2(sin(t), cos(t)) * 0.2;
    }
    vec3 col = 0.5 + 0.5 * cos(length(p) * uHueStep + vec3(0.0, 1.5, 3.0));
    col = acesApprox(col * uGlow);
    gl_FragColor = vec4(col, 1.0);
}
