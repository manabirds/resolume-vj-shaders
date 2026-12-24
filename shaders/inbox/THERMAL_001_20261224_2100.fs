/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours for Layer 4 main visual.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.3;
    
    float temp = sin(p.x * 3.0) * cos(p.y * 3.0) * 0.5 + 0.5 + uHeatBias;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.3;
    temp = clamp(temp + audioBoost, 0.0, 1.0);
    
    vec3 col = mix(vec3(0.0, 0.1, 0.5), vec3(1.0, 0.2, 0.8), temp);
    col = mix(col, vec3(1.0, 1.0, 0.2), smoothstep(0.7, 1.0, temp));
    
    float contour = abs(fract(temp * 10.0) - 0.5);
    col += vec3(1.0) * (1.0 - smoothstep(0.0, 0.1, contour)) * uContourBoost;
    
    gl_FragColor = vec4(col, 1.0);
}
