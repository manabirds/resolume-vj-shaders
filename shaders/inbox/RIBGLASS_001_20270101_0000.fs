/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Iridescent liquid light gradients bend and shimmer through periodic vertical fluted glass pillars that distort the background into chromatic ribbons.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float rib = sin(uv.x * uRibs * 6.2831853);
    vec2 refrUv = uv + vec2(rib * uRefraction, 0.0);
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (refrUv.y * uIridescence + t + vec3(0.0, 0.33, 0.67)));
    col *= (1.0 - abs(rib) * 0.3);
    col += vec3(0.1, 0.5, 0.8) * pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
