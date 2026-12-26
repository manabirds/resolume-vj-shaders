/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glowing double-helix strands intertwine vertically with pulsing pseudo-3D cross-bridges against a deep pitch-black environment. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * mat2(0.707, -0.707, 0.707, 0.707);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float y1 = sin(p.x * uTwist + t);
    float y2 = -y1;
    
    float d1 = abs(p.y - y1 * 0.3);
    float d2 = abs(p.y - y2 * 0.3);
    
    float rungs = step(0.85, abs(sin(p.x * uRungFreq + t * 2.0))) * step(abs(p.y), 0.3);
    
    float i1 = uGlow / (d1 + 0.005);
    float i2 = uGlow / (d2 + 0.005);
    float ir = rungs * 0.8 * (1.0 + audioMod);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * i1 + vec3(0.0, 1.0, 0.5) * i2 + vec3(1.0) * ir;
    col /= (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
