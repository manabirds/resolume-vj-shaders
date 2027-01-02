/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A symmetrical futuristic tunnel of rounded plasma arches recedes infinitely over a dark glossy wet mirror floor reflecting saturated cyan and magenta hues.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0);
    float bass = 0.22 + 0.14 * sin(t * 6.2831853);
    float audioL = pow(clamp(bass, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float horizon = 0.0;
    if (uv.y < horizon) {
        vec2 ruv = vec2(uv.x, 2.0 * horizon - uv.y);
        ruv.x += sin(ruv.y * 10.0 + t * 4.0) * uReflectBlur;
        float z = 1.0 / max(abs(ruv.y - horizon), 0.01);
        float id = floor(z * uArchSpacing - t * 2.0);
        float arch = smoothstep(0.05, 0.0, abs(abs(ruv.x) - (0.5 + 0.2 * sin(id)))) * (1.0 + audioL);
        col += vec3(0.0, 0.6, 1.0) * arch * exp(-z * 0.1 * uFogDensity) * 0.6;
    } else {
        float z = 1.0 / max(uv.y - horizon, 0.01);
        float id = floor(z * uArchSpacing - t * 2.0);
        float arch = smoothstep(0.03, 0.0, abs(abs(uv.x) - (0.5 + 0.2 * sin(id)))) * (1.0 + audioL);
        col += vec3(1.0, 0.1, 0.8) * arch * exp(-z * 0.1 * uFogDensity) * uGlow;
    }
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
