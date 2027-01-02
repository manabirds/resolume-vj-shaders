/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Full-frame thermographic heat kernels rise and coalesce across an overhead nadir viewport, carving razor-sharp contour isotherms from frigid obsidian valleys up into blazing amber-white convective peaks.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "contourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "heatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 infernoMap(float t) {
    vec3 c = vec3(0.0);
    if (t < 0.25) c = mix(vec3(0.0, 0.0, 0.2), vec3(0.3, 0.0, 0.5), t * 4.0);
    else if (t < 0.5) c = mix(vec3(0.3, 0.0, 0.5), vec3(0.8, 0.1, 0.3), (t - 0.25) * 4.0);
    else if (t < 0.75) c = mix(vec3(0.8, 0.1, 0.3), vec3(1.0, 0.5, 0.0), (t - 0.5) * 4.0);
    else c = mix(vec3(1.0, 0.5, 0.0), vec3(1.0, 1.0, 0.8), (t - 0.75) * 4.0);
    return c;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 p = uv * scale;
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    p.y -= t * 0.5;
    float n = 0.0;
    float amp = 0.5;
    vec2 shift = vec2(1.2, 1.7);
    for (int i = 0; i < 3; i++) {
        p += sin(p.yx * 1.5 + t * 0.2) * 0.3;
        n += amp * sin(p.x + cos(p.y + t));
        p = p * 2.0 + shift;
        amp *= 0.5;
    }
    float thermal = 0.5 + 0.5 * n + heatBias + audioMod * 0.3;
    thermal = clamp(thermal, 0.0, 1.0);
    vec3 col = infernoMap(thermal);
    float contour = abs(sin(thermal * 31.4159));
    contour = pow(1.0 - contour, 4.0) * contourBoost;
    col += vec3(contour);
    gl_FragColor = vec4(col, 1.0);
}
