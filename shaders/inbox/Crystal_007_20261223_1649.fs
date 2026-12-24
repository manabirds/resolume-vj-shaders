/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Dazzling Prismatic Crystal & Diamond Facet VJ visual",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 5,
      "MIN": 2,
      "MAX": 12
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    p += tCircle * 0.4;
    
    vec2 g = fract(p) - 0.5;
    float d = length(g);
    
    float audioBoost = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float caustic = sin(d * 15.0 - tCircle.y * 3.0 + audioBoost * 3.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.5, 0.9) * smoothstep(0.5, 0.0, d) * glowIntensity;
    col += vec3(0.8, 0.2, 0.9) * abs(caustic) * 0.5;
    
    gl_FragColor = vec4(col, 1.0);
}
