/*{ "ISFVSN": "2.0", "DESCRIPTION": "Full-frame thermal imaging visualization with dynamic isotherm contours and Inferno color ramp.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x * 4.0) * cos(p.y * 4.0) * 0.5 + 0.5;
}

vec3 infernoRamp(float t) {
    vec3 c = vec3(0.0);
    if (t < 0.25) c = mix(vec3(0.0, 0.0, 0.2), vec3(0.5, 0.0, 0.5), t * 4.0);
    else if (t < 0.5) c = mix(vec3(0.5, 0.0, 0.5), vec3(0.9, 0.2, 0.2), (t - 0.25) * 4.0);
    else if (t < 0.75) c = mix(vec3(0.9, 0.2, 0.2), vec3(1.0, 0.7, 0.1), (t - 0.5) * 4.0);
    else c = mix(vec3(1.0, 0.7, 0.1), vec3(1.0, 1.0, 1.0), (t - 0.75) * 4.0);
    return c;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    vec2 p = uv * uScale + tCircle * 0.4;
    float f = noise(p) + 0.5 * noise(p * 2.0 + tCircle);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float T = clamp(f + uHeatBias + audioBoost * 0.3, 0.0, 1.0);
    vec3 col = infernoRamp(T);
    float contour = abs(fract(T * 12.0) - 0.5) / fwidth(T * 12.0 + 1e-5);
    col += vec3(1.0, 0.8, 0.5) * uContourBoost * smoothstep(0.8, 0.0, contour);
    gl_FragColor = vec4(col, 1.0);
}
