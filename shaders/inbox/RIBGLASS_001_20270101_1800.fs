/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Vertical fluted glass ribs refract flowing opalescent liquid light gradients into shimmering chromatic bands.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRibs",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 4.0,
      "MAX": 64.0
    },
    {
      "NAME": "uRefraction",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float ribCoord = fract(uv.x * uRibs);
    float normalDist = sin(ribCoord * 6.283);
    vec2 refUv = uv + vec2(normalDist * uRefraction, 0.0);
    float flow = refUv.y * 2.0 + t + uAudioMid * 0.5;
    vec3 col = 0.5 + 0.5 * cos(flow * uIridescence + vec3(0.0, 2.0, 4.0));
    col += vec3(0.1, 0.4, 0.8) * abs(normalDist);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
