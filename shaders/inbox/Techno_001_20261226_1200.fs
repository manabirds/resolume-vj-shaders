/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy architectural Techno and Industrial VJ visuals constructed from brushed-metal brutalist gates feature orbiting point lights and sharp neon rim edges.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0,
      "MAX": 2
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 3,
      "MIN": 1,
      "MAX": 6
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 2
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0);
    vec2 p = uv * scale;
    float d = abs(p.x) + abs(p.y) - (1.5 + 0.2 * sin(t));
    float gate = smoothstep(0.05, 0.0, abs(d) - 0.1);
    vec3 metal = vec3(0.15, 0.18, 0.22) + vec3(0.8, 0.1, 0.2) * gate * glow;
    metal += vec3(0.1, 0.5, 0.8) * max(0.0, 1.0 - length(p) * 0.5);
    metal *= (1.0 + audioBass * 0.5);
    gl_FragColor = vec4(metal, 1.0);
}
