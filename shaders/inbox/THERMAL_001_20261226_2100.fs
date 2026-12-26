/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Vibrant thermal convection currents ripple across the viewport, bounded by razor-thin glowing isotherm lines that transition from cool violet to blinding white-hot cores.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
    return sin(p.x * 4.0) * cos(p.y * 4.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float bass = shapeAudio(uAudioLow);
    
    vec2 p = uv * uScale;
    p.y -= t * 0.5;
    
    float n1 = sin(p.x + cos(p.y + t)) * 0.5 + 0.5;
    float n2 = cos(p.y * 1.5 - sin(p.x * 1.5 - t)) * 0.5 + 0.5;
    float T = clamp((n1 + n2) * 0.5 + uHeatBias + bass * 0.3, 0.0, 1.0);
    
    vec3 col = vec3(0.0);
    if (T < 0.25) {
        col = mix(vec3(0.0, 0.0, 0.3), vec3(0.2, 0.0, 0.6), T * 4.0);
    } else if (T < 0.5) {
        col = mix(vec3(0.2, 0.0, 0.6), vec3(0.8, 0.0, 0.4), (T - 0.25) * 4.0);
    } else if (T < 0.75) {
        col = mix(vec3(0.8, 0.0, 0.4), vec3(1.0, 0.5, 0.0), (T - 0.5) * 4.0);
    } else {
        col = mix(vec3(1.0, 0.5, 0.0), vec3(1.0, 1.0, 0.9), (T - 0.75) * 4.0);
    }
    
    float contour = abs(fract(T * 12.0) - 0.5) / fwidth(T * 12.0);
    float contourLine = smoothstep(1.0, 0.2, contour) * uContourBoost;
    col += vec3(1.0, 1.0, 1.0) * contourLine;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
