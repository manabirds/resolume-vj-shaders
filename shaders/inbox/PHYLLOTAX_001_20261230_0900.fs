/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A gently twisted Fibonacci spiral of crisp diamond light nodes orbits a pitch-black central cavity, twinkling in propagating waves along sweeping interlocking parastichy curves.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "armA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "armB", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "nodeSize", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * speed, 8.0) * 0.785398;
    float audioBoost = shapeAudio(audioLow);
    
    float spiral = sin(armA * theta + armB * log(max(r, 1e-3)) - t) * 0.5 + 0.5;
    float nodes = pow(spiral, 4.0) * nodeSize * (1.0 + audioBoost);
    
    float centerGap = smoothstep(0.05, 0.15, r);
    
    vec3 col = vec3(0.1, 0.7, 1.0) * nodes * centerGap;
    col += vec3(0.8, 0.2, 0.9) * nodes * (1.0 - spiral) * centerGap;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
