/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An infinite tessellation of curved hyperbolic triangles scales toward the circular boundary, drifting continuously across non-Euclidean space with luminous gold rims.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
vec2 invertCircle(vec2 p, vec2 center, float radius) {
    vec2 d = p - center;
    float r2 = max(dot(d, d), 1e-5);
    return center + d * (radius * radius / r2);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float r = length(uv);
    vec3 col = vec3(0.0);
    if (r < 0.995) {
        vec2 p = uv * uScale;
        float invCount = 0.0;
        for (int i = 0; i < 16; i++) {
            if (length(p) > 1.0) {
                p = invertCircle(p, vec2(0.0), 1.0);
                invCount += 1.0;
            }
            p = mat2(cos(t * 0.1), -sin(t * 0.1), sin(t * 0.1), cos(t * 0.1)) * p;
            p *= 1.1;
        }
        float pat = sin(p.x * 6.0 + t) * cos(p.y * 6.0 - t);
        vec3 baseCol = 0.5 + 0.5 * cos(invCount * uHueStep + vec3(0.0, 2.0, 4.0));
        col = baseCol * abs(pat) * uGlow;
        float rim = smoothstep(0.95, 0.995, r);
        col = mix(col, vec3(1.0, 0.85, 0.4), rim * 1.5);
    }
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
