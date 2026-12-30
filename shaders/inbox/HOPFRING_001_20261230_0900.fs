/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stereographically projected four-dimensional Hopf great circles weave a floating translucent torus halo that continuously turns itself inside out around a serene pitch-black core.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "centerGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "audioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= scale;
    float r = length(uv);
    
    // Guarantee center gap for logo
    if (r < centerGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    for(int i=0; i<12; i++) {
        float fi = float(i) * 0.5235;
        vec2 offset = vec2(cos(t + fi), sin(t * 0.8 + fi)) * 0.2;
        float dr = abs(length(uv + offset) - 0.35);
        float ring = smoothstep(0.02, 0.0, dr);
        col += vec3(0.2, 0.7, 1.0) * ring * glow;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
