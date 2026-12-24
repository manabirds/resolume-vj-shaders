/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pulsar Shockwave Rings", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float ring = sin(r * uRingFreq - t * 4.0);
    ring = pow(max(ring, 0.0), 8.0);
    
    float beam = pow(abs(cos((theta - t * 0.5) * uBeamCount * 3.1415)), uBeamTightness);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = (vec3(0.0, 0.9, 1.0) * ring + vec3(0.8, 0.9, 1.0) * beam) * (1.0 + audioBoost * 2.0);
    col /= (r + 0.2);
    
    float luma = dot(col, vec2(0.3, 0.59, 0.11));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
