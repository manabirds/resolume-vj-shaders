/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (3.14159265 / 4.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float s = sin(r * uRingFreq - t * 4.0);
    float rings = pow(max(s, 0.0), 8.0);
    
    float rot = t * 0.5;
    float beams = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness);
    
    float core = 0.05 / (r + 0.02);
    core *= (1.0 + pow(clamp(audioBass, 0.0, 1.0), 2.5) * 3.0);
    
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 iceBlue = vec3(0.3, 0.6, 1.0);
    vec3 white = vec3(1.0);
    
    vec3 col = vec3(0.0);
    col += cyan * rings * (1.0 + audioMed * 2.0);
    col += iceBlue * beams * (0.8 + audioHigh);
    col += white * core;
    
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
