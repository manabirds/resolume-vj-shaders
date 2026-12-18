/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 infernoPalette(float t) {
    vec3 col = vec3(0.0);
    if (t < 0.25) {
        col = mix(vec3(0.0, 0.0, 0.2), vec3(0.3, 0.0, 0.5), t * 4.0);
    } else if (t < 0.5) {
        col = mix(vec3(0.3, 0.0, 0.5), vec3(0.8, 0.1, 0.4), (t - 0.25) * 4.0);
    } else if (t < 0.75) {
        col = mix(vec3(0.8, 0.1, 0.4), vec3(1.0, 0.6, 0.1), (t - 0.5) * 4.0);
    } else {
        col = mix(vec3(1.0, 0.6, 0.1), vec3(1.0, 1.0, 0.8), (t - 0.75) * 4.0);
    }
    return col;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * speed, 8.0) / 8.0;
    float theta = tLoop * 6.2831853;
    vec2 tCircle = vec2(cos(theta), sin(theta));

    vec2 p = uv * uScale;
    vec2 q = p + vec2(tCircle.x * 0.5, tCircle.y * 0.5);
    float n = fbm(q + fbm(q + tCircle));

    float audioBoost = pow(clamp(audioLow + uAudioLow, 0.0, 1.0), 2.5);
    float T = clamp(n + uHeatBias + audioBoost * 0.3, 0.0, 1.0);

    vec3 col = infernoPalette(T);

    float contour = abs(sin(T * 30.0));
    contour = pow(contour, 2.0);
    col += vec3(1.0, 0.9, 0.7) * contour * uContourBoost;

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
