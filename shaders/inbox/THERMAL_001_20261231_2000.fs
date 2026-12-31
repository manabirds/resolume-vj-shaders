/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A dynamic thermography heat-map fills the full frame with swirling Inferno temperature gradients and precise glowing isotherm contour lines.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float n = 0.0;
    for (int i = 0; i < 4; i++) {
        float fi = float(i) + 1.0;
        n += sin(p.x * fi + t) * cos(p.y * fi - t) / fi;
    }
    
    float temp = clamp(0.5 + 0.5 * n + uHeatBias + audioMod * 0.2, 0.0, 1.0);
    
    vec3 col = vec3(0.0);
    if (temp < 0.25) {
        col = mix(vec3(0.0, 0.0, 0.3), vec3(0.5, 0.0, 0.5), temp * 4.0);
    } else if (temp < 0.5) {
        col = mix(vec3(0.5, 0.0, 0.5), vec3(0.9, 0.1, 0.2), (temp - 0.25) * 4.0);
    } else if (temp < 0.75) {
        col = mix(vec3(0.9, 0.1, 0.2), vec3(1.0, 0.6, 0.0), (temp - 0.5) * 4.0);
    } else {
        col = mix(vec3(1.0, 0.6, 0.0), vec3(1.0, 1.0, 0.9), (temp - 0.75) * 4.0);
    }
    
    float contour = abs(sin(temp * 30.0));
    contour = pow(contour, 4.0) * uContourBoost;
    col += vec3(1.0) * contour;
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
