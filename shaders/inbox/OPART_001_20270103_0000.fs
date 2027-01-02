/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hypnotic high-contrast geometric arcs warp through a spherical lens distortion field to create an intense optical illusion on a pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 25.0 }, { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 30.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float bulgeFactor = 1.0 + uBulge / (r + 0.2) + bass * 0.5;
    vec2 warpedUV = uv * bulgeFactor;
    
    float pattern = sin(length(warpedUV) * uArcFreq - t * 4.0);
    float lineMask = smoothstep(0.4, 0.5, abs(pattern));
    
    vec3 col = vec3(0.1, 0.85, 0.95) * lineMask + vec3(0.9, 0.9, 1.0) * pow(lineMask, 4.0);
    col = col / (1.0 + col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
