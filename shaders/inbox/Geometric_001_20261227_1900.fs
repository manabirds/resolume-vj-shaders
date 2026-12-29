/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An infinite architectural tunnel built from interlocking sacred geometry polygons pulsates outward with glowing wireframe edges and kaleidoscope symmetry.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float segmentAngle = 6.2831853 / uSides;
    float d = abs(mod(a + t, segmentAngle) - segmentAngle * 0.5) * r;
    
    float tunnel = fract(log(r) - t * 0.5);
    float audioShaped = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float line = smoothstep(0.03, 0.0, d) * tunnel;
    
    col += vec3(0.2, 0.8, 1.0) * line * uGlow * (1.0 + audioShaped * 2.0);
    
    col = clamp((1.0 - exp(-col * 1.3)), 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
