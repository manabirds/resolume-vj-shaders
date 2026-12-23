/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Polyrhythmic suspended pendulum orbs [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float distSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float cycle = loopProgress * 6.2831853;
    float pulse = shapeAudio(uAudioMid) * 1.8;
    
    vec3 col = vec3(0.0);
    vec2 pivot = vec2(0.0, 0.45);
    
    // Constant 20 bound loop
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 1.0 + fi * uDetune;
        float maxAngle = 0.55 + fi * 0.015;
        float theta = sin(cycle * freq) * maxAngle;
        float armLength = 0.55 + fi * 0.012;
        
        vec2 orbPos = pivot + vec2(sin(theta), -cos(theta)) * armLength;
        
        // Thread line SDF
        float dLine = distSegment(uv, pivot, orbPos);
        float lineGlow = smoothstep(0.002, 0.0, dLine) * 0.6 + 0.0004 / (dLine + 0.003);
        
        // Orb SDF
        float dOrb = length(uv - orbPos);
        float orbGlow = (uOrbSize * 0.6) / (dOrb + 0.005);
        float orbCore = smoothstep(uOrbSize * 0.7, 0.0, dOrb);
        
        vec3 orbColor = mix(vec3(0.2, 0.8, 1.0), vec3(0.8, 0.25, 0.95), fi / 20.0);
        vec3 white = vec3(1.0, 1.0, 1.0);
        
        col += orbColor * (orbGlow * 0.8 + lineGlow * 0.35);
        col += white * (orbCore * 1.5 + orbGlow * pulse);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
