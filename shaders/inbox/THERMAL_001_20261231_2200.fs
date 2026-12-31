/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Dynamic thermography heat-map gradients flow across the viewport, outlined by sharp glowing isotherm contour bands of intense temperature.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float n1 = sin(p.x + t) * cos(p.y - t);
    float n2 = sin(p.x * 1.5 - t * 1.2) * cos(p.y * 1.5 + t * 0.8);
    float temp = 0.5 + 0.5 * sin(n1 + n2 + uHeatBias + audioBoost * 0.5);
    
    float contours = smoothstep(0.04, 0.0, abs(fract(temp * 10.0) - 0.5)) * uContourBoost;
    
    vec3 col = vec3(0.0);
    // Inferno color ramp: cobalt -> violet -> magenta -> orange -> yellow
    if (temp < 0.25) {
        col = mix(vec3(0.0, 0.0, 0.3), vec3(0.4, 0.0, 0.6), temp * 4.0);
    } else if (temp < 0.5) {
        col = mix(vec3(0.4, 0.0, 0.6), vec3(0.8, 0.1, 0.4), (temp - 0.25) * 4.0);
    } else if (temp < 0.75) {
        col = mix(vec3(0.8, 0.1, 0.4), vec3(1.0, 0.6, 0.0), (temp - 0.5) * 4.0);
    } else {
        col = mix(vec3(1.0, 0.6, 0.0), vec3(1.0, 1.0, 0.8), (temp - 0.75) * 4.0);
    }
    
    col += vec3(1.0) * contours;
    col = col / (col + vec3(1.0));
    
    gl_FragColor = vec4(col, 1.0);
}
