/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Buoyant thermal convection plumes rise through an inferno heat-map field sliced by crisp screen-space derivative isotherm contour lines across the entire frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p.y -= t * 0.4;
    float n = sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t) + sin(length(p) - t * 0.5);
    float temp = clamp(n * 0.5 + 0.5 + uHeatBias + kick * 0.2, 0.0, 1.0);
    
    vec3 col = mix(vec3(0.0, 0.1, 0.4), vec3(0.8, 0.1, 0.6), smoothstep(0.0, 0.5, temp));
    col = mix(col, vec3(1.0, 0.9, 0.1), smoothstep(0.5, 1.0, temp));
    
    float contour = abs(fract(temp * 12.0) - 0.5) / fwidth(temp * 12.0);
    col += vec3(1.0) * (1.0 - min(contour, 1.0)) * uContourBoost;
    
    gl_FragColor = vec4(col, 1.0);
}
