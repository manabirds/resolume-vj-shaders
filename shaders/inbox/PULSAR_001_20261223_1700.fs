/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pulsar shockwave rings with symmetric rotating beams", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float ringArg = r * uRingFreq - t * 3.0;
    float rings = pow(max(sin(ringArg), 0.0), 8.0) * (1.0 + audioKick * 2.0);
    
    float beamAngle = theta - t * 0.5;
    float beams = pow(abs(cos(beamAngle * uBeamCount)), uBeamTightness);
    
    float core = 0.02 / (r + 0.01) * (0.5 + audioKick * 1.5);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * rings;
    col += vec3(0.6, 0.2, 1.0) * beams * 0.7;
    col += vec3(1.0, 1.0, 1.0) * core;
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
