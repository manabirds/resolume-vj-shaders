/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Multiple logarithmic plasma arms accelerate inward around a blazing central singularity, filling the entire frame with sheared spiral filaments and gravitational swirl.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float logSpiral = log(max(r, 0.001)) * uSpiral - theta * uArms + t;
    float plasma = sin(logSpiral + audioP * 3.0) * 0.5 + 0.5;
    plasma += 0.25 * sin(r * 12.0 - t * 2.0);
    float core = smoothstep(0.4, 0.0, r) * (1.5 + audioP * 2.0);
    vec3 col = mix(vec3(0.02, 0.05, 0.15), vec3(0.0, 0.8, 0.9), plasma);
    col = mix(col, vec3(0.5, 0.1, 0.8), pow(r, 0.7));
    col += vec3(1.0, 0.8, 0.3) * core * uGlow;
    col *= smoothstep(1.2, 0.2, r);
    gl_FragColor = vec4(col, 1.0);
}
