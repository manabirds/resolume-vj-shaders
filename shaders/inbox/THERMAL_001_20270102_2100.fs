/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vibrant heat-map contours shift and swirl across the viewport, tracing glowing isotherm temperature boundaries.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.3;
    float h = 0.5 + 0.5 * sin(p.x * 3.0 + t) * cos(p.y * 3.0 - t) + 0.2 * sin((p.x + p.y) * 2.0);
    h = clamp(h + uHeatBias + audio * 0.2, 0.0, 1.0);
    
    float contours = abs(sin(h * 31.4159265));
    contours = pow(contours, 1.0 / max(uContourBoost, 0.1));
    
    vec3 col = mix(vec3(0.0, 0.2, 0.6), vec3(0.5, 0.0, 0.8), h);
    col = mix(col, vec3(1.0, 0.2, 0.8), smoothstep(0.3, 0.7, h));
    col = mix(col, vec3(1.0, 0.9, 0.1), smoothstep(0.7, 1.0, h));
    
    col += vec3(1.0 - contours) * 0.6;
    gl_FragColor = vec4(col, 1.0);
}
