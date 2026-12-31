/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Heavy metallic industrial plates and ribbed structures lock into place under sharp neon rim lighting.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float d = length(gv);
    float plate = smoothstep(0.45, 0.43, max(abs(gv.x), abs(gv.y)));
    float bevel = smoothstep(0.43, 0.4, max(abs(gv.x), abs(gv.y)));
    
    vec3 col = vec3(0.15) * plate;
    col += vec3(0.8, 0.2, 0.1) * (bevel - plate);
    
    float bassMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    col += vec3(0.1, 0.8, 1.0) * smoothstep(0.1, 0.0, d) * (1.0 + bassMod);
    
    gl_FragColor = vec4(col, 1.0);
}
