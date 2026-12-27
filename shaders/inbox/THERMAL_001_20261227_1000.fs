/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "Superheated convective plumes billow upward from the bottom border across a full-frame infrared temperature field, etching razor-sharp quantized isotherm contours around swirling hot pockets.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    uv *= uScale;
    float heat = 0.5 + 0.5 * sin(uv.x * 2.0 + t) * cos(uv.y * 2.0 - t * 1.5);
    heat = clamp(heat + uHeatBias, 0.0, 1.0);
    vec3 col = mix(vec3(0.0, 0.1, 0.4), vec3(0.9, 0.1, 0.6), heat);
    col = mix(col, vec3(1.0, 0.9, 0.2), pow(heat, 3.0));
    float contour = abs(sin(heat * 20.0));
    col += vec3(1.0) * smoothstep(0.9, 1.0, contour) * uContourBoost;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
