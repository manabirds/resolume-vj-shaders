/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, int n, float m) {
  float an = 3.14159265 / float(n);
  float en = 3.14159265 / m;
  vec2 acs = vec2(cos(an), sin(an));
  vec2 ecs = vec2(cos(en), sin(en));
  float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
  p = length(p) * vec2(cos(bn), abs(sin(bn)));
  p -= r * acs;
  p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
  return length(p) * sign(p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float t = mod(TIME * speed, 8.0) / 8.0;
  float angle = t * 6.2831853;
  
  vec3 col = vec3(0.0);
  
  // Audio pulse for pop bounce
  float bounce = 1.0 + (audioBass * 0.3 + 0.2 * sin(phase * 6.2831853));
  
  // Plump central glossy heart with specular highlight
  vec2 hp = uv * 2.2 / bounce;
  hp.y -= 0.1;
  float dHeart = sdHeart(hp);
  
  if (dHeart < 0.0) {
    // Glossy 2.5D lighting
    float spec = smoothstep(0.4, 0.0, length(hp - vec2(0.15, 0.4)));
    vec3 heartCol = mix(primaryColor.rgb, vec3(1.0, 0.8, 0.9), -dHeart * 2.0);
    heartCol += vec3(spec * 0.8);
    col += heartCol * glowIntensity;
  }
  
  // Rim glow
  float rim = 0.04 / (abs(dHeart) + 0.02);
  col += primaryColor.rgb * rim * 0.8;
  
  // Twinkling background stars & bokeh
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float offsetTime = angle + fi * 1.570796;
    vec2 pos = vec2(
      sin(offsetTime * 0.7 + fi) * 0.6,
      cos(offsetTime * 0.5 + fi * 2.0) * 0.5
    );
    
    vec2 sp = uv - pos;
    float star = sdStar(sp, 0.12, 5, 2.0);
    float stGlow = 0.02 / (abs(star) + 0.01) * (0.6 + 0.4 * sin(offsetTime * 4.0));
    
    vec3 starCol = mix(vec3(1.0, 0.9, 0.2), vec3(0.2, 0.9, 1.0), sin(fi + hueShift * 3.14));
    col += starCol * stGlow * glowIntensity;
  }
  
  // Layer 3 alpha rule (max channel)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
