/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours with Inferno palette.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    float thermalVal = sin(p.x + t + tCircle.x) * cos(p.y - t + tCircle.y) + 0.5;
    thermalVal = clamp(thermalVal + uHeatBias + shapeAudio(uAudioLow) * 0.3, 0.0, 1.0);
    
    float contours = step(0.9, fract(thermalVal * 10.0));
    
    vec3 col = mix(vec3(0.0, 0.0, 0.5), vec3(1.0, 0.2, 0.8), thermalVal);
    col = mix(col, vec3(1.0, 0.9, 0.2), pow(thermalVal, 3.0));
    col += vec3(1.0) * contours * uContourBoost;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    gl_FragColor = vec4(col, 1.0);
}
