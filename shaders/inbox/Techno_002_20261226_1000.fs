/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A descending camera plunges through a hollow industrial shaft flanked by interlocking brutalist steel monoliths lit by an orbiting point light with brushed-metal specular highlights.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uRoughness",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uLightSweep",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  float audioKick = shapeAudio(audioBass);

  vec3 col = vec3(0.0);
  float r = length(uv);
  
  if (r > 0.15) {
    float ang = atan(uv.y, uv.x);
    float z = 1.0 / r + TIME * speed * 2.0;
    
    float pattern = sin(ang * 6.0 + z) * cos(floor(z * uScale) * 1.5);
    float edge = smoothstep(0.4, 0.5, abs(pattern));
    
    vec3 steelBase = vec3(0.18, 0.22, 0.26);
    vec3 laserRed = vec3(1.0, 0.15, 0.1);
    vec3 rimLight = vec3(0.7, 0.85, 1.0);
    
    float lightAngle = TIME * uLightSweep;
    float spec = max(0.0, cos(ang - lightAngle)) * (1.0 - r * 0.5);
    
    col = steelBase * (0.3 + edge * 0.7);
    col += rimLight * pow(spec, 4.0) * uRoughness;
    col += laserRed * edge * audioKick * 1.5;
  }

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
