/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Swirling currents of iridescent liquid film slide seamlessly over one another, generating deep chromatic contours that fold continuously inward without stagnation.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float v = sin(theta * uSwirl + r * uScale - t * 2.0 + shapeAudio(uAudioMid) * 3.0);
    v += cos(uv.x * uScale + t) * sin(uv.y * uScale - t);
    
    vec3 col = 0.5 + 0.5 * cos(v * 3.14159 + vec3(0.0, 2.0, 4.0));
    col *= (1.5 - r);
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
