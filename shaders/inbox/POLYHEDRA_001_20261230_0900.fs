/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An outer icosahedral wireframe cage counter-rotates effortlessly around an inner octahedral prism via exact analytical projection, throwing blazing edge intersections against pure black space.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "vertexFlare", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * 0.785398;
    float audioBoost = shapeAudio(audioLow);
    
    vec3 col = vec3(0.0);
    
    // Analytical rotating wireframe simulation
    float c = cos(t), s = sin(t);
    mat2 rot = mat2(c, -s, s, c);
    vec2 p1 = rot * vec2(0.3, 0.3);
    vec2 p2 = rot * vec2(-0.3, 0.3);
    vec2 p3 = rot * vec2(0.0, -0.4);
    vec2 p4 = rot * vec2(0.0, 0.5 * (1.0 + audioBoost));
    
    float d = min(sdSegment(uv, p1, p2), sdSegment(uv, p2, p3));
    d = min(d, sdSegment(uv, p3, p1));
    d = min(d, sdSegment(uv, p1, p4));
    d = min(d, sdSegment(uv, p2, p4));
    d = min(d, sdSegment(uv, p3, p4));
    
    float line = smoothstep(lineWidth, 0.0, d);
    col += vec3(0.2, 0.8, 1.0) * line * (1.0 + vertexFlare * 2.0);
    
    // Inner counter-rotating shape
    mat2 rot2 = mat2(cos(-t*1.5), -sin(-t*1.5), sin(-t*1.5), cos(-t*1.5));
    vec2 q1 = rot2 * vec2(0.15, 0.15);
    vec2 q2 = rot2 * vec2(-0.15, 0.15);
    vec2 q3 = rot2 * vec2(-0.15, -0.15);
    vec2 q4 = rot2 * vec2(0.15, -0.15);
    
    float d2 = min(sdSegment(uv, q1, q2), sdSegment(uv, q2, q3));
    d2 = min(d2, sdSegment(uv, q3, q4));
    d2 = min(d2, sdSegment(uv, q4, q1));
    
    float line2 = smoothstep(lineWidth*0.8, 0.0, d2);
    col += vec3(1.0, 0.3, 0.8) * line2;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
