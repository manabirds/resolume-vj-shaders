/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Heavy metallic industrial gates feature orbiting point light specular highlights and sharp neon edge glows.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uRoughness",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * speed * 0.1, 1.0);
    
    vec2 grid = abs(fract(uv * uScale + loopProg) - 0.5);
    float line = smoothstep(0.05, 0.0, min(grid.x, grid.y));
    
    vec3 normal = normalize(vec3(grid.x, grid.y, 0.5));
    vec3 lightDir = normalize(vec3(cos(loopProg * 6.2831853), sin(loopProg * 6.2831853), 0.8));
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 col = vec3(0.15, 0.18, 0.22) * (diff + 0.2);
    col += vec3(1.0, 0.2, 0.1) * line * uGlow;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
