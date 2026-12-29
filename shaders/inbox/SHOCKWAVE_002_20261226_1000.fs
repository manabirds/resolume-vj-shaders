/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Concentric high-energy blast shells erupt from the origin and split into prismatically dispersed RGB shockfronts trailing jagged radial plasma spikes across pitch black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phase = mod(t - float(i) * 0.75 + kick * 0.4, 3.0);
            float radius = phase * 0.35 + 0.1;
            float noise = sin(a * 12.0 + t * 3.0) * uJaggedness;
            float distR = abs(r - (radius - uDispersion));
            float distG = abs(r - radius);
            float distB = abs(r - (radius + uDispersion));
            
            float intR = smoothstep(0.02, 0.0, distR - noise);
            float intG = smoothstep(0.02, 0.0, distG - noise);
            float intB = smoothstep(0.02, 0.0, distB - noise);
            
            float atten = 1.0 / (phase + 0.2);
            col += vec3(intR, intG, intB) * atten * (1.0 + kick * 2.0);
        }
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
