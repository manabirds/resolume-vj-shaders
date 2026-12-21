/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4] High-speed 3D neon hexagon gate tunnel",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.8660254, 0.5, 0.57735027);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float audio = shapeAudio(uAudioBass);
    float z = mod(TIME * uSpeed * 4.0, 8.0);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        float depth = float(i) * 0.5 + fract(z);
        vec2 p = uv * depth;
        float hex = abs(sdHexagon(p, 0.4 + audio * 0.1)) - 0.01;
        float beam = smoothstep(0.03, 0.0, hex);
        vec3 gateCol = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.0, 0.5), fract(float(i) * 0.1));
        col += gateCol * beam * (1.0 / (depth * depth)) * uGlowIntensity;
    }
    
    gl_FragColor = vec4(col, 1.0);
}
