/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Blazing convective heat waves roll across a fluctuating temperature field with neon-cyan cold sinks and white-hot blistering core ridges.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float noise(vec2 p) {
    return sin(p.x) * cos(p.y);
}
float fbm(vec2 p, float t) {
    float f = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 3; i++) {
        f += amp * noise(p + t);
        p *= 2.0;
        amp *= 0.5;
    }
    return f;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.3, 8.0);
    vec2 p = uv * uScale;
    float f = fbm(p + vec2(0.0, t), t);
    float bass = shapeAudio(uAudioLow);
    float temp = clamp(f * 0.5 + 0.5 + uHeatBias + bass * 0.3, 0.0, 1.0);
    float contour = abs(sin(temp * 25.0)) * uContourBoost;
    vec3 col = vec3(0.0, 0.2, 0.8) * (1.0 - temp);
    col = mix(col, vec3(0.8, 0.0, 0.6), smoothstep(0.2, 0.6, temp));
    col = mix(col, vec3(1.0, 0.8, 0.1), smoothstep(0.6, 0.9, temp));
    col += vec3(1.0, 1.0, 1.0) * smoothstep(0.92, 0.98, temp) * 1.5;
    col += vec3(0.2, 0.9, 1.0) * contour * 0.8;
    col *= uGlow;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
