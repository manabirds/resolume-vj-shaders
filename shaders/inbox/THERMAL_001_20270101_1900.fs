/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A dynamic thermography heat-map shifts through deep indigo, fiery orange, and blinding white isotherm contour bands representing turbulent thermal convection.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 p = uv * uScale + vec2(sin(t), cos(t * 0.7));
    float heat = 0.5 + 0.5 * sin(p.x * 3.0 + t) * cos(p.y * 3.0 - t) + uHeatBias;
    heat += 0.2 * sin(length(p) * 4.0 - t * 2.0);
    heat = clamp(heat, 0.0, 1.0);
    heat += 0.2 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = mix(vec3(0.0, 0.0, 0.5), vec3(1.0, 0.2, 0.8), heat);
    col = mix(col, vec3(1.0, 1.0, 0.2), pow(heat, 3.0));
    float contour = step(0.9, fract(heat * 15.0)) * uContourBoost;
    col += vec3(contour);
    gl_FragColor = vec4(col, 1.0);
}
