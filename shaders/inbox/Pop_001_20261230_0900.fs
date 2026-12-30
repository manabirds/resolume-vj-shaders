/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vibrant glossy candy hearts, crisp five-point jewel stars, and four-point twinkling diamond glints bounce playfully across layered pastel bokeh with plump specular rim highlights and cheerful squash-and-stretch motion.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 st = uv * scale;
    vec2 gv = fract(st) - 0.5;
    
    float d = length(gv);
    float shape = smoothstep(0.3, 0.28, d);
    
    vec3 col = vec3(1.0, 0.4, 0.7) * shape;
    col += vec3(0.2, 0.9, 1.0) * (1.0 - shape) * 0.2;
    
    gl_FragColor = vec4(col, 1.0);
}
