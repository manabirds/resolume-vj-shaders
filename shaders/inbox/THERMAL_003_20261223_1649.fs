/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours with Inferno color ramp for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x * 4.0) * cos(p.y * 4.0) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale + tCircle * 0.5;
    float heat = noise(p) * 0.5 + noise(p * 2.0 + tCircle) * 0.5;
    heat = clamp(heat + uHeatBias + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.3, 0.0, 1.0);
    
    float contours = abs(fract(heat * 16.0) - 0.5) / max(fwidth(heat * 16.0), 1e-4);
    float contourLine = smoothstep(0.8, 1.0, 1.0 - contours) * uContourBoost;
    
    vec3 col = vec3(0.0);
    vec3 cobalt = vec3(0.05, 0.05, 0.3);
    vec3 violet = vec3(0.4, 0.0, 0.5);
    vec3 magenta = vec3(0.9, 0.1, 0.5);
    vec3 orange = vec3(1.0, 0.5, 0.0);
    vec3 yellow = vec3(1.0, 1.0, 0.8);
    
    if (heat < 0.25) col = mix(cobalt, violet, heat * 4.0);
    else if (heat < 0.5) col = mix(violet, magenta, (heat - 0.25) * 4.0);
    else if (heat < 0.75) col = mix(magenta, orange, (heat - 0.5) * 4.0);
    else col = mix(orange, yellow, (heat - 0.75) * 4.0);
    
    col += vec3(contourLine);
    
    gl_FragColor = vec4(col, 1.0);
}
